---
title: "Lessons from three weeks of running a faceless AI video channel"
description: "Three weeks running a faceless short-video channel in a storytelling niche. The pipeline, what worked, what didn't. The channel name stays out."
pubDate: 2026-12-17
tags:
  - AI video
  - TikTok
  - YouTube
  - Instagram
  - automation
draft: true
---

I've spent the last three weeks on a small experiment. A faceless channel of short AI reenactments, storytelling niche, vertical video. The same files go to TikTok, Instagram, and YouTube. The channel name and the account links stay out of this draft.

I'm a support engineer, not a film student. I wanted a pipeline I could run on a schedule, with an assistant doing most of the cutting. This is how it's actually going. If I don't have a number, I say so.

## The idea

The format is simple. A story from a service job becomes a short vertical reenactment: invented characters, no real names, no real businesses, no graphic stuff on camera. Every video is labeled as AI-generated. The first one went up on November 10, 2026. It was a story I knew well enough to judge the tone before I adapted anyone else's.

After that, most stories come from public first-person posts. Each one gets anonymized before it becomes a script. I also ask people to send their own stories, and there's an end card on the videos that points to that.

There's a side series too: short historical parodies, clearly labeled as not real stories, kept separate from the numbered main series. A few of those cuts are already finished and waiting.

## The pipeline

By mid-November this had settled into a daily loop.

### Where the stories come from

There's an overnight hunt. Unused stories go into a queue as short beat sheets: setting, the rude moment, the worker's reaction, the payoff. Duplicates get skipped. I started with a story I knew, so the first video would be one I could stand behind.

### The script

Early videos opened with a setup card that named the place and the situation. That was easy to follow and easy to scroll past. From November 13 on I switched the opening to a punchy hook line in the first second and a half, the sharpest true moment in the story, then cut straight into the scene. Every shot still gets a burned-in caption so it reads with the sound off. The videos are a numbered series, because a series gives people a reason to follow. Each one ends on the payoff, then a short end card: like and follow, and a line asking for story submissions.

The original plan had A/B "vote for the ending" cards. I dropped those before they went out; they make sense as a growth trick, but not before the account has an audience. Gift and diamond asks did go in early captions, then came back out on November 18. TikTok Video Gifts need 10,000 followers, Instagram Gifts need 500, and YouTube Super Thanks needs the Partner Program. Asking for gifts before anyone can send them just looks spammy.

### Cutting it

The assistant builds each video scene by scene as short AI clips, then joins them in ffmpeg. Every second or so gets a frame check for the usual AI tells: bad hands, morphing faces, garbled text, cloned extras, a gesture that makes the wrong person look like the one doing the thing. A clip can get up to three takes, or it gets trimmed. Dialogue stays in front. Background music is only royalty-free, commercially cleared beds (I've been using Mixkit tracks), ducked under the voices, never a trending song and never a copyrighted TikTok sound. Files get compressed and checked with ffprobe before they go anywhere.

### Getting it posted

This part caused more trouble than the videos. Buffer needs a public URL it can pull the file from. I first used litterbox on catbox.moe. It worked until it didn't: on the morning of November 19 the upload API returned HTTP 500s for about fifteen minutes, then later that day the links 404'd and a whole batch of scheduled posts errored out. Permanent catbox links, x0.at, and pomf2.lain.la all got rejected by Buffer with "Video could not be read from its URL." The host Buffer would actually accept was uguu.se, which deletes files after three hours. So now there's a refresh step before each posting slot: re-upload, point the scheduled post at the new link, confirm it still plays. Miss that window and the post fails.

Instagram (a reel plus a Story) and YouTube Shorts get scheduled in Buffer, with YouTube often a few minutes after Instagram so we stay under Buffer's limit of two YouTube posts in any rolling 24 hours. TikTok is different. I'll get to that.

The weekday rhythm as of early December is two main-series videos a day, at 9 AM and 2 PM Central. I briefly tried three a day — 9 AM, 2 PM, and 7 PM — and cut it back on November 19. The YouTube limit made the third Short a daily headache, and two solid posts beat three rushed ones. History-parody videos, when they go out, get uploaded directly so they don't burn that Buffer quota. Instagram Stories cap a clip at about 61 seconds, so the longer parody cuts get a slightly faster Story version.

I post the TikTok copies myself from my phone, with TikTok's AI-generated label turned on. Every morning I get both files and their captions.

## What has worked

A real pipeline beats a pile of one-off videos. The overnight hunt, the beat sheets, the numbered series, and the fixed posting times are the reason this is still running three weeks later. By December 2 the main series was up to episode 47, plus the parody parts, which lines up with the "about 48 Shorts" I had on YouTube that morning.

Buffer is fine for Instagram and YouTube. Reels, Stories, and Shorts have gone out reliably once the file link is fresh. Direct uploads in the apps work when I need to dodge Buffer's YouTube quota. That's how one of the parody videos went up on December 1.

Hook first, then the scene. The setup cards were clear and slow. Opening on the outrageous line is a better use of the first two seconds. Skipping the A/B ending cards, and taking the gift asks back out of the captions, were the right calls for a new account.

Anonymizing the stories is non-negotiable. Invented characters, no readable IDs, no real store names, nothing graphic on camera, AI labels on. That's the difference between a reenactment channel and a problem.

The first video was one I could stand behind. Starting with a story I knew meant I could judge the tone before I started adapting other people's posts. It's also the video I later put a little paid reach behind.

The parody series is a good second format. It's clearly not a real story, it isn't mixed into the numbered line, and people can want the next part in a way a one-off story doesn't always do.

## What hasn't

Views are not followers. In mid-November I ran a TikTok Promote on that first video, aimed at more views. It did what I paid for: about 20,000 views, and three new followers. That's a views campaign working as designed, not a content failure, but it's a lousy way to grow an account. Most of those views were people who scrolled past in a second or two. If I promote again, the goal is more followers or profile visits, on a video that already earned some comments or follows on its own, and I will judge it on follows.

YouTube is the slowest room in the house. On the morning of December 2 I had something like 48 Shorts on the channel and still only one subscriber. People can watch a Short in the feed and swipe on without ever landing on the channel. I have not sat down with YouTube Studio and pulled a full view breakdown yet, so I'm not going to guess at averages. <!-- TODO: add YouTube Studio view averages, watch time, and traffic sources once reviewed -->

Instagram has grown, but the follows are noisy. As of about 1:51 PM Central on December 2, the Instagram account had 87 followers and was following 160 accounts. That's up from 48 followers on November 19 and 86 on November 30 (85 the next day, then 87). A slow, careful follow-and-comment routine around other accounts in the same niche has not produced follow-backs from people in that niche. A lot of the follower graph looks like spam or off-topic accounts. Comments on the videos themselves have been thin: on November 12, none of the first nine YouTube Shorts had comments, and a week in late November had a single real reply worth answering, on episode 37.

TikTok does not like scheduled posts from Buffer. Starting around November 12, Buffer posts to TikTok got flagged as possible spam more than once. There were slider captchas when the assistant tried to work in a browser, and after a November 18 flag I pulled TikTok out of Buffer for good. I looked, and I could not find a reliable trick for making Buffer post to TikTok without that happening. Buffer also confirmed that videos it publishes to TikTok can't be Promoted, which is another reason the phone app is the right path. I still don't have a solid current TikTok follower count written down beyond the early days — one follower on November 11, plus those three from the mid-November Promote — so I'm not going to invent one. <!-- TODO: add current TikTok follower count and organic view stats from TikTok Studio -->

File hosting will quietly break your schedule. litterbox's 500s and 404s, hosts Buffer refused to read, and uguu's three-hour expiry have all eaten posts. On November 20, expired links meant the 2 PM Instagram reel and Story for episode 29 never went out, and both of that day's YouTube uploads failed. Only episode 28's Instagram reel and Story made it. We later re-uploaded the misses.

A single usage cap can zero the channel. November 21, 22, and 23 went out with no new videos, because I hit a usage limit on the assistant and nothing got made. That's three dark days in a row on a channel that was trying to teach the algorithm a schedule. Two videos a day only works if production actually runs.

I started a second TikTok promotion around December 1–2, this time with a followers goal in mind. It was approved and running late on December 1, and I also got "creative rejected" notices that didn't map cleanly to a second video — I had only picked one. I don't have results for that campaign yet. <!-- TODO: add Dec 1–2 TikTok Promote results: spend, views, follows, and what the rejection was -->

## Lessons I'm keeping

Schedule from a host that will still be there at post time, or refresh the link close enough to the slot that it can't expire. Compress and actually play the file before Buffer sees it. One of the first parody uploads went up truncated, with no moov atom, and Buffer rejected it until it was re-encoded.

Don't spend paid reach on a "more views" goal if what you want is a following. Pin the best work, keep the bio to one line about what the account is, and put the series name in the video, not just the description.

Label the AI content. Keep the music cleared. Don't buy fake followers. TikTok was already twitchy with this account in the first week, and fake engagement is a good way to get the For You page to stop showing you to anyone.

Two videos a day, at the same times, is enough. Three looked ambitious and ran into a platform limit I should have planned for.

And I should have been watching retention, not just posting volume. A stack of Shorts with one subscriber is a signal, not a mystery. The first two seconds and a reason to follow the series are the actual product.

## What's next

On December 2 I changed the voice of the main series. Starting with the next morning's videos, every story is told in the first person by the worker. The parody cuts stay in the parody voice. I also asked for more stories where the worker gets even or puts the customer in their place — petty revenge, malicious compliance, a clean comeback — and widened the hunt. I want the comments to feel like a place for people who do this work, not a pile of "wow, crazy" replies.

The rest of the to-do list is unglamorous and specific: pull real YouTube and TikTok Studio numbers instead of guessing; finish posting the parody cuts that are already edited; keep pinning a short series comment on new YouTube Shorts; and, if I spend on Promote again, use a followers goal, more than one already-proven video if I can, and judge it on follows.

I'm not monetizing this yet, and I'm not close. TikTok's Creator Rewards program wants around 10,000 followers and 100,000 views in 30 days, and it pays on videos over a minute. Most of these cuts are still under a minute on purpose. YouTube's Partner Program is 1,000 subscribers and, for Shorts, 10 million Shorts views in 90 days. Instagram Gifts start at 500 followers. Those are targets, not something I'm going to pretend is around the corner.

If the first-person cuts and the worker-gets-even stories change the numbers, I'll write that up too — with the real stats, or not at all.
